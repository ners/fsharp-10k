namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2774 =
    | Foo of Foo2773
    | Bar

[<RequireQualifiedAccess>]
module Foo2774 =
    let foo: Foo2774 = Foo2774.Foo Foo2773.foo

    let tryGetFoo (foo: Foo2774) : Foo2773 option =
        match foo with
        | Foo2774.Foo foo -> Some foo
        | Foo2774.Bar -> None
