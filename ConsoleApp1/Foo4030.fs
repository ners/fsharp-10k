namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4030 =
    | Foo of Foo4029
    | Bar

[<RequireQualifiedAccess>]
module Foo4030 =
    let foo: Foo4030 = Foo4030.Foo Foo4029.foo

    let tryGetFoo (foo: Foo4030) : Foo4029 option =
        match foo with
        | Foo4030.Foo foo -> Some foo
        | Foo4030.Bar -> None
