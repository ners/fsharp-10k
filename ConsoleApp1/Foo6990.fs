namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6990 = Foo of Foo6989 | Bar

[<RequireQualifiedAccess>]
module Foo6990 =
    let foo: Foo6990 = Foo6990.Foo Foo6989.foo
