namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6039 =
    | Foo of Foo6038
    | Bar

[<RequireQualifiedAccess>]
module Foo6039 =
    let foo: Foo6039 = Foo6039.Foo Foo6038.foo

    let tryGetFoo (foo: Foo6039) : Foo6038 option =
        match foo with
        | Foo6039.Foo foo -> Some foo
        | Foo6039.Bar -> None
