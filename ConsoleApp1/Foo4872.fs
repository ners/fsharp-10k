namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4872 =
    | Foo of Foo4871
    | Bar

[<RequireQualifiedAccess>]
module Foo4872 =
    let foo: Foo4872 = Foo4872.Foo Foo4871.foo

    let tryGetFoo (foo: Foo4872) : Foo4871 option =
        match foo with
        | Foo4872.Foo foo -> Some foo
        | Foo4872.Bar -> None
