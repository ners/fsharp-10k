namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1716 =
    | Foo of Foo1715
    | Bar

[<RequireQualifiedAccess>]
module Foo1716 =
    let foo: Foo1716 = Foo1716.Foo Foo1715.foo

    let tryGetFoo (foo: Foo1716) : Foo1715 option =
        match foo with
        | Foo1716.Foo foo -> Some foo
        | Foo1716.Bar -> None
