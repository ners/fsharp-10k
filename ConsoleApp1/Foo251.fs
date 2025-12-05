namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo251 =
    | Foo of Foo250
    | Bar

[<RequireQualifiedAccess>]
module Foo251 =
    let foo: Foo251 = Foo251.Foo Foo250.foo

    let tryGetFoo (foo: Foo251) : Foo250 option =
        match foo with
        | Foo251.Foo foo -> Some foo
        | Foo251.Bar -> None
