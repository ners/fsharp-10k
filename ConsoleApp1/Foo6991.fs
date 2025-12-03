namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6991 = Foo of Foo6990 | Bar

[<RequireQualifiedAccess>]
module Foo6991 =
    let foo: Foo6991 = Foo6991.Foo Foo6990.foo
