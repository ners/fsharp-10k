namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1794 =
    | Foo of Foo1793
    | Bar

[<RequireQualifiedAccess>]
module Foo1794 =
    let foo: Foo1794 = Foo1794.Foo Foo1793.foo

    let tryGetFoo (foo: Foo1794) : Foo1793 option =
        match foo with
        | Foo1794.Foo foo -> Some foo
        | Foo1794.Bar -> None
