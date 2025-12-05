namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2484 =
    | Foo of Foo2483
    | Bar

[<RequireQualifiedAccess>]
module Foo2484 =
    let foo: Foo2484 = Foo2484.Foo Foo2483.foo

    let tryGetFoo (foo: Foo2484) : Foo2483 option =
        match foo with
        | Foo2484.Foo foo -> Some foo
        | Foo2484.Bar -> None
