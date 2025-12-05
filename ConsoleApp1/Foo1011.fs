namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1011 =
    | Foo of Foo1010
    | Bar

[<RequireQualifiedAccess>]
module Foo1011 =
    let foo: Foo1011 = Foo1011.Foo Foo1010.foo

    let tryGetFoo (foo: Foo1011) : Foo1010 option =
        match foo with
        | Foo1011.Foo foo -> Some foo
        | Foo1011.Bar -> None
