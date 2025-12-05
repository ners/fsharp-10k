namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo514 =
    | Foo of Foo513
    | Bar

[<RequireQualifiedAccess>]
module Foo514 =
    let foo: Foo514 = Foo514.Foo Foo513.foo

    let tryGetFoo (foo: Foo514) : Foo513 option =
        match foo with
        | Foo514.Foo foo -> Some foo
        | Foo514.Bar -> None
