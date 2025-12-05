namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4628 =
    | Foo of Foo4627
    | Bar

[<RequireQualifiedAccess>]
module Foo4628 =
    let foo: Foo4628 = Foo4628.Foo Foo4627.foo

    let tryGetFoo (foo: Foo4628) : Foo4627 option =
        match foo with
        | Foo4628.Foo foo -> Some foo
        | Foo4628.Bar -> None
