namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6618 = Foo of Foo6617 | Bar

[<RequireQualifiedAccess>]
module Foo6618 =
    let foo: Foo6618 = Foo6618.Foo Foo6617.foo
