namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1949 =
    | Foo of Foo1948
    | Bar

[<RequireQualifiedAccess>]
module Foo1949 =
    let foo: Foo1949 = Foo1949.Foo Foo1948.foo

    let tryGetFoo (foo: Foo1949) : Foo1948 option =
        match foo with
        | Foo1949.Foo foo -> Some foo
        | Foo1949.Bar -> None
