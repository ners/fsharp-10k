namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4798 =
    | Foo of Foo4797
    | Bar

[<RequireQualifiedAccess>]
module Foo4798 =
    let foo: Foo4798 = Foo4798.Foo Foo4797.foo

    let tryGetFoo (foo: Foo4798) : Foo4797 option =
        match foo with
        | Foo4798.Foo foo -> Some foo
        | Foo4798.Bar -> None
