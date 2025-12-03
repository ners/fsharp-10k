namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6610 = Foo of Foo6609 | Bar

[<RequireQualifiedAccess>]
module Foo6610 =
    let foo: Foo6610 = Foo6610.Foo Foo6609.foo
