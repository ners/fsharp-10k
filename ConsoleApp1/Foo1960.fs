namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1960 =
    | Foo of Foo1959
    | Bar

[<RequireQualifiedAccess>]
module Foo1960 =
    let foo: Foo1960 = Foo1960.Foo Foo1959.foo

    let tryGetFoo (foo: Foo1960) : Foo1959 option =
        match foo with
        | Foo1960.Foo foo -> Some foo
        | Foo1960.Bar -> None
