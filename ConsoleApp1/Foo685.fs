namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo685 =
    | Foo of Foo684
    | Bar

[<RequireQualifiedAccess>]
module Foo685 =
    let foo: Foo685 = Foo685.Foo Foo684.foo

    let tryGetFoo (foo: Foo685) : Foo684 option =
        match foo with
        | Foo685.Foo foo -> Some foo
        | Foo685.Bar -> None
