namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4590 =
    | Foo of Foo4589
    | Bar

[<RequireQualifiedAccess>]
module Foo4590 =
    let foo: Foo4590 = Foo4590.Foo Foo4589.foo

    let tryGetFoo (foo: Foo4590) : Foo4589 option =
        match foo with
        | Foo4590.Foo foo -> Some foo
        | Foo4590.Bar -> None
