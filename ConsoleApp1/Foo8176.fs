namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8176 =
    | Foo of Foo8175
    | Bar

[<RequireQualifiedAccess>]
module Foo8176 =
    let foo: Foo8176 = Foo8176.Foo Foo8175.foo

    let tryGetFoo (foo: Foo8176) : Foo8175 option =
        match foo with
        | Foo8176.Foo foo -> Some foo
        | Foo8176.Bar -> None
