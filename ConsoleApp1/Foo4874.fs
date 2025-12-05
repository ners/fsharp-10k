namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4874 =
    | Foo of Foo4873
    | Bar

[<RequireQualifiedAccess>]
module Foo4874 =
    let foo: Foo4874 = Foo4874.Foo Foo4873.foo

    let tryGetFoo (foo: Foo4874) : Foo4873 option =
        match foo with
        | Foo4874.Foo foo -> Some foo
        | Foo4874.Bar -> None
