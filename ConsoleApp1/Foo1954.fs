namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1954 =
    | Foo of Foo1953
    | Bar

[<RequireQualifiedAccess>]
module Foo1954 =
    let foo: Foo1954 = Foo1954.Foo Foo1953.foo

    let tryGetFoo (foo: Foo1954) : Foo1953 option =
        match foo with
        | Foo1954.Foo foo -> Some foo
        | Foo1954.Bar -> None
