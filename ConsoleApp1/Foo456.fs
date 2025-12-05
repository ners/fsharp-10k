namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo456 =
    | Foo of Foo455
    | Bar

[<RequireQualifiedAccess>]
module Foo456 =
    let foo: Foo456 = Foo456.Foo Foo455.foo

    let tryGetFoo (foo: Foo456) : Foo455 option =
        match foo with
        | Foo456.Foo foo -> Some foo
        | Foo456.Bar -> None
