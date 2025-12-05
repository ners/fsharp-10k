namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6221 =
    | Foo of Foo6220
    | Bar

[<RequireQualifiedAccess>]
module Foo6221 =
    let foo: Foo6221 = Foo6221.Foo Foo6220.foo

    let tryGetFoo (foo: Foo6221) : Foo6220 option =
        match foo with
        | Foo6221.Foo foo -> Some foo
        | Foo6221.Bar -> None
