namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1930 =
    | Foo of Foo1929
    | Bar

[<RequireQualifiedAccess>]
module Foo1930 =
    let foo: Foo1930 = Foo1930.Foo Foo1929.foo

    let tryGetFoo (foo: Foo1930) : Foo1929 option =
        match foo with
        | Foo1930.Foo foo -> Some foo
        | Foo1930.Bar -> None
