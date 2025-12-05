namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3939 =
    | Foo of Foo3938
    | Bar

[<RequireQualifiedAccess>]
module Foo3939 =
    let foo: Foo3939 = Foo3939.Foo Foo3938.foo

    let tryGetFoo (foo: Foo3939) : Foo3938 option =
        match foo with
        | Foo3939.Foo foo -> Some foo
        | Foo3939.Bar -> None
