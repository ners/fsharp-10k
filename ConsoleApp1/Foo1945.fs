namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1945 =
    | Foo of Foo1944
    | Bar

[<RequireQualifiedAccess>]
module Foo1945 =
    let foo: Foo1945 = Foo1945.Foo Foo1944.foo

    let tryGetFoo (foo: Foo1945) : Foo1944 option =
        match foo with
        | Foo1945.Foo foo -> Some foo
        | Foo1945.Bar -> None
