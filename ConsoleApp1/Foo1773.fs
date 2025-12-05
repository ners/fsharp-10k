namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1773 =
    | Foo of Foo1772
    | Bar

[<RequireQualifiedAccess>]
module Foo1773 =
    let foo: Foo1773 = Foo1773.Foo Foo1772.foo

    let tryGetFoo (foo: Foo1773) : Foo1772 option =
        match foo with
        | Foo1773.Foo foo -> Some foo
        | Foo1773.Bar -> None
