namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4615 =
    | Foo of Foo4614
    | Bar

[<RequireQualifiedAccess>]
module Foo4615 =
    let foo: Foo4615 = Foo4615.Foo Foo4614.foo

    let tryGetFoo (foo: Foo4615) : Foo4614 option =
        match foo with
        | Foo4615.Foo foo -> Some foo
        | Foo4615.Bar -> None
