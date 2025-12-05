namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1889 =
    | Foo of Foo1888
    | Bar

[<RequireQualifiedAccess>]
module Foo1889 =
    let foo: Foo1889 = Foo1889.Foo Foo1888.foo

    let tryGetFoo (foo: Foo1889) : Foo1888 option =
        match foo with
        | Foo1889.Foo foo -> Some foo
        | Foo1889.Bar -> None
