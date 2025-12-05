namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo740 =
    | Foo of Foo739
    | Bar

[<RequireQualifiedAccess>]
module Foo740 =
    let foo: Foo740 = Foo740.Foo Foo739.foo

    let tryGetFoo (foo: Foo740) : Foo739 option =
        match foo with
        | Foo740.Foo foo -> Some foo
        | Foo740.Bar -> None
