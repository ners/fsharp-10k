namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6937 =
    | Foo of Foo6936
    | Bar

[<RequireQualifiedAccess>]
module Foo6937 =
    let foo: Foo6937 = Foo6937.Foo Foo6936.foo

    let tryGetFoo (foo: Foo6937) : Foo6936 option =
        match foo with
        | Foo6937.Foo foo -> Some foo
        | Foo6937.Bar -> None
