namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6226 =
    | Foo of Foo6225
    | Bar

[<RequireQualifiedAccess>]
module Foo6226 =
    let foo: Foo6226 = Foo6226.Foo Foo6225.foo

    let tryGetFoo (foo: Foo6226) : Foo6225 option =
        match foo with
        | Foo6226.Foo foo -> Some foo
        | Foo6226.Bar -> None
