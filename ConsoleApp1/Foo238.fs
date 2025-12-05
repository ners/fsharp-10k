namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo238 =
    | Foo of Foo237
    | Bar

[<RequireQualifiedAccess>]
module Foo238 =
    let foo: Foo238 = Foo238.Foo Foo237.foo

    let tryGetFoo (foo: Foo238) : Foo237 option =
        match foo with
        | Foo238.Foo foo -> Some foo
        | Foo238.Bar -> None
