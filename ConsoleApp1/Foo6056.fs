namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6056 =
    | Foo of Foo6055
    | Bar

[<RequireQualifiedAccess>]
module Foo6056 =
    let foo: Foo6056 = Foo6056.Foo Foo6055.foo

    let tryGetFoo (foo: Foo6056) : Foo6055 option =
        match foo with
        | Foo6056.Foo foo -> Some foo
        | Foo6056.Bar -> None
