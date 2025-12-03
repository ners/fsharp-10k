namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6151 = Foo of Foo6150 | Bar

[<RequireQualifiedAccess>]
module Foo6151 =
    let foo: Foo6151 = Foo6151.Foo Foo6150.foo
