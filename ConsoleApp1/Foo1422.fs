namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1422 =
    | Foo of Foo1421
    | Bar

[<RequireQualifiedAccess>]
module Foo1422 =
    let foo: Foo1422 = Foo1422.Foo Foo1421.foo

    let tryGetFoo (foo: Foo1422) : Foo1421 option =
        match foo with
        | Foo1422.Foo foo -> Some foo
        | Foo1422.Bar -> None
