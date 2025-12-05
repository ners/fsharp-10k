namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1906 =
    | Foo of Foo1905
    | Bar

[<RequireQualifiedAccess>]
module Foo1906 =
    let foo: Foo1906 = Foo1906.Foo Foo1905.foo

    let tryGetFoo (foo: Foo1906) : Foo1905 option =
        match foo with
        | Foo1906.Foo foo -> Some foo
        | Foo1906.Bar -> None
