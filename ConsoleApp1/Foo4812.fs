namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4812 =
    | Foo of Foo4811
    | Bar

[<RequireQualifiedAccess>]
module Foo4812 =
    let foo: Foo4812 = Foo4812.Foo Foo4811.foo

    let tryGetFoo (foo: Foo4812) : Foo4811 option =
        match foo with
        | Foo4812.Foo foo -> Some foo
        | Foo4812.Bar -> None
