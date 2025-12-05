namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1888 =
    | Foo of Foo1887
    | Bar

[<RequireQualifiedAccess>]
module Foo1888 =
    let foo: Foo1888 = Foo1888.Foo Foo1887.foo

    let tryGetFoo (foo: Foo1888) : Foo1887 option =
        match foo with
        | Foo1888.Foo foo -> Some foo
        | Foo1888.Bar -> None
