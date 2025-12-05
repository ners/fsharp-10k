namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1423 =
    | Foo of Foo1422
    | Bar

[<RequireQualifiedAccess>]
module Foo1423 =
    let foo: Foo1423 = Foo1423.Foo Foo1422.foo

    let tryGetFoo (foo: Foo1423) : Foo1422 option =
        match foo with
        | Foo1423.Foo foo -> Some foo
        | Foo1423.Bar -> None
