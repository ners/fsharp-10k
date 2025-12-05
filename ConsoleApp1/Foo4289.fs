namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4289 =
    | Foo of Foo4288
    | Bar

[<RequireQualifiedAccess>]
module Foo4289 =
    let foo: Foo4289 = Foo4289.Foo Foo4288.foo

    let tryGetFoo (foo: Foo4289) : Foo4288 option =
        match foo with
        | Foo4289.Foo foo -> Some foo
        | Foo4289.Bar -> None
