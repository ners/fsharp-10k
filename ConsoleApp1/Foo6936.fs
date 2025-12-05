namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6936 =
    | Foo of Foo6935
    | Bar

[<RequireQualifiedAccess>]
module Foo6936 =
    let foo: Foo6936 = Foo6936.Foo Foo6935.foo

    let tryGetFoo (foo: Foo6936) : Foo6935 option =
        match foo with
        | Foo6936.Foo foo -> Some foo
        | Foo6936.Bar -> None
