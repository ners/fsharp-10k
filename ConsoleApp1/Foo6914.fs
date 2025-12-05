namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6914 =
    | Foo of Foo6913
    | Bar

[<RequireQualifiedAccess>]
module Foo6914 =
    let foo: Foo6914 = Foo6914.Foo Foo6913.foo

    let tryGetFoo (foo: Foo6914) : Foo6913 option =
        match foo with
        | Foo6914.Foo foo -> Some foo
        | Foo6914.Bar -> None
