namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1401 =
    | Foo of Foo1400
    | Bar

[<RequireQualifiedAccess>]
module Foo1401 =
    let foo: Foo1401 = Foo1401.Foo Foo1400.foo

    let tryGetFoo (foo: Foo1401) : Foo1400 option =
        match foo with
        | Foo1401.Foo foo -> Some foo
        | Foo1401.Bar -> None
