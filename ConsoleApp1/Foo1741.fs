namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1741 =
    | Foo of Foo1740
    | Bar

[<RequireQualifiedAccess>]
module Foo1741 =
    let foo: Foo1741 = Foo1741.Foo Foo1740.foo

    let tryGetFoo (foo: Foo1741) : Foo1740 option =
        match foo with
        | Foo1741.Foo foo -> Some foo
        | Foo1741.Bar -> None
