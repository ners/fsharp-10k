namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6268 =
    | Foo of Foo6267
    | Bar

[<RequireQualifiedAccess>]
module Foo6268 =
    let foo: Foo6268 = Foo6268.Foo Foo6267.foo

    let tryGetFoo (foo: Foo6268) : Foo6267 option =
        match foo with
        | Foo6268.Foo foo -> Some foo
        | Foo6268.Bar -> None
