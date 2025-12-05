namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4162 =
    | Foo of Foo4161
    | Bar

[<RequireQualifiedAccess>]
module Foo4162 =
    let foo: Foo4162 = Foo4162.Foo Foo4161.foo

    let tryGetFoo (foo: Foo4162) : Foo4161 option =
        match foo with
        | Foo4162.Foo foo -> Some foo
        | Foo4162.Bar -> None
