namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo892 = Foo of Foo891 | Bar

[<RequireQualifiedAccess>]
module Foo892 =
    let foo: Foo892 = Foo892.Foo Foo891.foo
