namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3502 =
    | Foo of Foo3501
    | Bar

[<RequireQualifiedAccess>]
module Foo3502 =
    let foo: Foo3502 = Foo3502.Foo Foo3501.foo

    let tryGetFoo (foo: Foo3502) : Foo3501 option =
        match foo with
        | Foo3502.Foo foo -> Some foo
        | Foo3502.Bar -> None
