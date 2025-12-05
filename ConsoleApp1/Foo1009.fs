namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1009 =
    | Foo of Foo1008
    | Bar

[<RequireQualifiedAccess>]
module Foo1009 =
    let foo: Foo1009 = Foo1009.Foo Foo1008.foo

    let tryGetFoo (foo: Foo1009) : Foo1008 option =
        match foo with
        | Foo1009.Foo foo -> Some foo
        | Foo1009.Bar -> None
