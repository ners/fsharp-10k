namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6103 =
    | Foo of Foo6102
    | Bar

[<RequireQualifiedAccess>]
module Foo6103 =
    let foo: Foo6103 = Foo6103.Foo Foo6102.foo

    let tryGetFoo (foo: Foo6103) : Foo6102 option =
        match foo with
        | Foo6103.Foo foo -> Some foo
        | Foo6103.Bar -> None
