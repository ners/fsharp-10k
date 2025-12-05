namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3617 =
    | Foo of Foo3616
    | Bar

[<RequireQualifiedAccess>]
module Foo3617 =
    let foo: Foo3617 = Foo3617.Foo Foo3616.foo

    let tryGetFoo (foo: Foo3617) : Foo3616 option =
        match foo with
        | Foo3617.Foo foo -> Some foo
        | Foo3617.Bar -> None
