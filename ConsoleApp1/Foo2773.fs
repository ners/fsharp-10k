namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2773 =
    | Foo of Foo2772
    | Bar

[<RequireQualifiedAccess>]
module Foo2773 =
    let foo: Foo2773 = Foo2773.Foo Foo2772.foo

    let tryGetFoo (foo: Foo2773) : Foo2772 option =
        match foo with
        | Foo2773.Foo foo -> Some foo
        | Foo2773.Bar -> None
