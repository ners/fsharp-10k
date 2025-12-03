namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6165 = Foo of Foo6164 | Bar

[<RequireQualifiedAccess>]
module Foo6165 =
    let foo: Foo6165 = Foo6165.Foo Foo6164.foo
