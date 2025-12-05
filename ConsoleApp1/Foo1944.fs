namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1944 =
    | Foo of Foo1943
    | Bar

[<RequireQualifiedAccess>]
module Foo1944 =
    let foo: Foo1944 = Foo1944.Foo Foo1943.foo

    let tryGetFoo (foo: Foo1944) : Foo1943 option =
        match foo with
        | Foo1944.Foo foo -> Some foo
        | Foo1944.Bar -> None
