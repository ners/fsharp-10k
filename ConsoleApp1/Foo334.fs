namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo334 =
    | Foo of Foo333
    | Bar

[<RequireQualifiedAccess>]
module Foo334 =
    let foo: Foo334 = Foo334.Foo Foo333.foo

    let tryGetFoo (foo: Foo334) : Foo333 option =
        match foo with
        | Foo334.Foo foo -> Some foo
        | Foo334.Bar -> None
