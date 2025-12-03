namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo655 = Foo of Foo654 | Bar

[<RequireQualifiedAccess>]
module Foo655 =
    let foo: Foo655 = Foo655.Foo Foo654.foo
