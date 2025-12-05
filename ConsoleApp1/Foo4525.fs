namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4525 =
    | Foo of Foo4524
    | Bar

[<RequireQualifiedAccess>]
module Foo4525 =
    let foo: Foo4525 = Foo4525.Foo Foo4524.foo

    let tryGetFoo (foo: Foo4525) : Foo4524 option =
        match foo with
        | Foo4525.Foo foo -> Some foo
        | Foo4525.Bar -> None
