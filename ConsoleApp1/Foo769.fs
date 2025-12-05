namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo769 =
    | Foo of Foo768
    | Bar

[<RequireQualifiedAccess>]
module Foo769 =
    let foo: Foo769 = Foo769.Foo Foo768.foo

    let tryGetFoo (foo: Foo769) : Foo768 option =
        match foo with
        | Foo769.Foo foo -> Some foo
        | Foo769.Bar -> None
