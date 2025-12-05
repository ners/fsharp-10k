namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1959 =
    | Foo of Foo1958
    | Bar

[<RequireQualifiedAccess>]
module Foo1959 =
    let foo: Foo1959 = Foo1959.Foo Foo1958.foo

    let tryGetFoo (foo: Foo1959) : Foo1958 option =
        match foo with
        | Foo1959.Foo foo -> Some foo
        | Foo1959.Bar -> None
