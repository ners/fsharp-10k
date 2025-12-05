namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4319 =
    | Foo of Foo4318
    | Bar

[<RequireQualifiedAccess>]
module Foo4319 =
    let foo: Foo4319 = Foo4319.Foo Foo4318.foo

    let tryGetFoo (foo: Foo4319) : Foo4318 option =
        match foo with
        | Foo4319.Foo foo -> Some foo
        | Foo4319.Bar -> None
